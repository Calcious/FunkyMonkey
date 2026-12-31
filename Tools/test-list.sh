#!/bin/bash
# Reads the test sources and lists what is in them, without Unity.
# Usage: Tools/test-list.sh tests [folder]   one line per test method: platform, full class name, method, marks (quiet, explicit or -), file
#        Tools/test-list.sh quiet [folder]   full names of the tests marked [Category("Quiet")]
# SharedStateGuard writes the list that Unity itself sees to Logs/test-names.txt; Tools/test.sh compares the two.
cd "$(dirname "$0")/.." || exit 1
find "${2:-Assets/Tests}" -name '*.cs' -print0 | sort -z | xargs -0 perl -e '
  my $mode = shift @ARGV;
  for my $file (@ARGV) {
    open(my $in, "<", $file) or die "cannot read $file"; my $text; { local $/; $text = <$in>; } close $in; $text =~ s/\r//g;
    my $platform = $file =~ m{/PlayMode/} ? "PlayMode" : "EditMode";
    $text =~ s{/\*.*?\*/}{}gs; $text =~ s{//[^\n]*}{}g;
    my ($space) = $text =~ /\bnamespace\s+([\w.]+)/; my ($class, $of_class, $wait) = ("", "", "");
    for my $line (split /\n/, $text) {
      my $rest = $line; $wait .= $1 while $rest =~ s/^(\s*\[(?:[^\[\]"]|"[^"]*"|\[[^\]]*\])*\])//;   # attributes at the start of the line
      if (my ($found) = $line =~ /\bclass\s+(\w+)/) { if ($line =~ /^\s{0,4}\S/) { $class = $found; $of_class = $wait; } $wait = ""; next; }   # helper classes inside a test class stand further in
      next if $rest =~ /^\s*$/;
      if ($wait =~ /[\[,]\s*(?:Test|UnityTest|TestCase|TestCaseSource|Theory)\b/ && $rest =~ /^\s*public\s+(?:async\s+)?[\w.<>\[\]]+\s+(\w+)\s*\(/) {
        my $name = $1; my @k; push @k, "explicit" if "$of_class$wait" =~ /[\[,]\s*Explicit\b/; push @k, "quiet" if "$of_class$wait" =~ /Category\("Quiet"\)/;
        if ($mode eq "tests") { print join("\t", $platform, "$space.$class", $name, (@k ? join(",", @k) : "-"), $file), "\n"; }
        elsif ("@k" =~ /quiet/) { print "$space.$class.$name\n"; }
      }
      $wait = "";
    }
  }' "$1"
