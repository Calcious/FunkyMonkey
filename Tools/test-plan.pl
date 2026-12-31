#!/usr/bin/perl
# The arithmetic behind Tools/test.sh: which classes, in which parts, and what came out. Called only from there.
use strict; use warnings;
my $what = shift @ARGV;
sub lines { my $f = shift; open(my $in, '<', $f) or return (); my @l = <$in>; s/\r?\n$// for @l; return @l; }
sub short { (my $n = shift) =~ s/^.*\.//; return $n; }

if ($what eq 'plan') {
  my ($mode, $out, $groups, $times, $chunk) = @ARGV;
  my (%class, %by_short, %quiet, %took, @asked);   # n: tests that run by themselves; asked: those that only run on request
  for (lines("$out/tests.txt")) {
    my ($platform, $name, $test, $marks, $file) = split /\t/;
    $class{$name} ||= { platform => $platform, n => 0, file => $file }; $by_short{short($name)} = $name;
    if ($marks =~ /explicit/) { push @asked, "$name.$test"; next; }
    $class{$name}{n}++; $quiet{$name}{$test} = 1 if $marks =~ /quiet/;
  }
  for (lines($times)) { my ($test, $s) = split /\t/; $took{$test} = $s; }

  # the map from files to classes
  my (%named, @rules, %special, %extra); my $bad = 0;
  for my $line (lines($groups)) {
    next if $line =~ /^\s*(#|$)/;
    my ($left, $right) = $line =~ /^(.*?)\s*:\s+(.*)$/ or do { print "Tools/test-groups.txt, not understood: $line\n"; $bad = 1; next };
    my @names = split " ", $right;
    if ($left eq "on request") { $special{$left} = \@names; next; }
    if ($left =~ /^extra (\w+)$/) { $extra{$1} = \@names; next; }
    for (@names) {
      next if $_ eq 'EditMode/*';
      $named{$_} = 1;
      unless ($by_short{$_}) { print "Tools/test-groups.txt names $_, which does not exist\n"; $bad = 1; }
    }
    if ($left =~ /^(smoke|slow)$/) { $special{$left} = \@names } else { push @rules, [qr/$left/, \@names]; }
  }
  my $all_edit = grep { $_ eq 'EditMode/*' } @{ $special{smoke} || [] };
  for my $name (sort keys %class) {
    next if !$class{$name}{n} || $named{short($name)} || $all_edit && $class{$name}{platform} eq 'EditMode';
    print "The test class $name ($class{$name}{file}) is in no group: name it in Tools/test-groups.txt\n"; $bad = 1;
  }
  my %request = map { $_ => 0 } @{ $special{"on request"} || [] };   # a class, or class.test
  for my $test (@asked) {
    my ($c, $m) = $test =~ /(\w+)\.(\w+)$/; my @by = grep { exists $request{$_} } ($c, "$c.$m");
    if (@by) { $request{$_}++ for @by } else { print "$test is marked [Explicit] and would silently never run: name it under \"on request\" in Tools/test-groups.txt\n"; $bad = 1; }
  }
  for (sort keys %request) { unless ($request{$_}) { print "Tools/test-groups.txt names $_ under \"on request\", but no such [Explicit] test exists\n"; $bad = 1; } }
  exit 2 if $bad;
  if (open(my $f, ">", "$out/on-request.txt")) { print $f map { "$_ ($request{$_})\n" } sort keys %request; }
  for my $group (sort keys %extra) {
    for my $n (@{ $extra{$group} }) { unless (grep { /\.\Q$n\E(\.|$)/ } @asked) { print "Tools/test-groups.txt names $n in the extra group $group, but no such [Explicit] test exists\n"; exit 2; } }
  }
  if ($mode =~ /^extra (.*)/) {   # one part, chosen by name: full names of tests instead of classes
    my @pick = @{ $extra{$1} || [] }; unless (@pick) { print "No extra group $1 in Tools/test-groups.txt; there are: ", join(", ", sort keys %extra), "\n"; exit 2; }
    my @tests = grep { my $t = $_; grep { $t =~ /\.\Q$_\E(\.|$)/ } @pick } @asked; my $s = 30; $s += $took{$_} || 60 for @tests;
    open(my $f, ">", "$out/plan.txt") or die; print $f join("\t", "extra-$1", "PlayMode", "extra", int($s), join(" ", @tests)), "\n"; exit 0;
  }

  my %take;
  if ($mode eq 'full') { %take = map { $_ => 1 } keys %class; }
  else {
    my %slow = map { $_ => 1 } @{ $special{slow} || [] };
    for my $n (@{ $special{smoke} }) {
      if ($n eq 'EditMode/*') { $take{$_} = 1 for grep { $class{$_}{platform} eq 'EditMode' && !$slow{short($_)} } keys %class; }
      else { $take{$by_short{$n}} = 1; }
    }
    my @unknown;
    for my $file (grep { m{^(Assets|Packages|ProjectSettings)/} && !/InitTestScene/ } lines("$out/files.txt")) {
      my $hit = 0;
      for my $name (keys %class) { if ($class{$name}{file} eq $file) { $take{$name} = 1; $hit = 1; } }
      for my $r (@rules) { if ($file =~ $r->[0]) { $take{$by_short{$_}} = 1 for @{ $r->[1] }; $hit = 1; } }
      push @unknown, $file if !$hit && $file !~ m{^Assets/Tests/EditMode/|\.meta$};
    }
    if (@unknown) { print "No group knows these files. Add a line to Tools/test-groups.txt:\n", map({ "  $_\n" } @unknown); exit 2; }
  }
  delete $take{$_} for grep { !$class{$_}{n} } keys %take;   # only on request

  # quiet tests apart from the others, also within one class
  my (%loud, %hush);
  for my $name (keys %take) {
    my $q = scalar keys %{ $quiet{$name} || {} }; my ($known, $s_loud, $s_hush) = (0, 0, 0);
    for my $t (grep { index($_, "$name.") == 0 } keys %took) {
      $known++; if ($quiet{$name}{short($t)}) { $s_hush += $took{$t} } else { $s_loud += $took{$t} }
    }
    my $guess = $class{$name}{platform} eq 'PlayMode' ? 12 : 0.1;   # seconds for a test nobody has timed yet
    $loud{$name} = $known ? $s_loud : $guess * ($class{$name}{n} - $q) if $q < $class{$name}{n};
    $hush{$name} = $s_hush || $guess * $q if $q;
  }
  my @parts;
  for my $platform ('PlayMode', 'EditMode') {
    my @names = sort { $loud{$b} <=> $loud{$a} || $a cmp $b } grep { $class{$_}{platform} eq $platform } keys %loud;
    next unless @names;
    my $sum = 0; $sum += $loud{$_} for @names;
    my $count = $platform eq 'EditMode' ? 1 : int($sum / $chunk + 0.999) || 1;
    my @bins = map { { s => 0, c => [] } } 1 .. $count;
    for my $n (@names) {   # the longest first, always into the emptiest part
      my ($least) = sort { $a->{s} <=> $b->{s} } @bins; $least->{s} += $loud{$n}; push @{ $least->{c} }, $n;
    }
    my $i = 0;
    for (grep { @{ $_->{c} } } @bins) { $i++; push @parts, [ $platform eq 'EditMode' ? 'edit' : "play$i", $platform, 'any', $_->{s}, $_->{c} ]; }
  }
  @parts = sort { $b->[3] <=> $a->[3] } @parts;   # the longest parts first, so that both lanes end at about the same time
  for my $platform ('EditMode', 'PlayMode') {
    my @names = sort grep { $class{$_}{platform} eq $platform } keys %hush; next unless @names;
    my $s = 0; $s += $hush{$_} for @names;
    push @parts, [ 'quiet-' . ($platform eq 'EditMode' ? 'edit' : 'play'), $platform, 'quiet', $s, \@names ];
  }
  open(my $plan, '>', "$out/plan.txt") or die;
  print $plan join("\t", @{$_}[0 .. 2], int($_->[3] + 0.5), join(' ', @{ $_->[4] })), "\n" for @parts;
  exit 0;
}

if ($what eq 'describe') {
  my ($out) = @ARGV; my ($s, $q, $n, %c) = (0, 0, 0);
  for (lines("$out/plan.txt")) { my @f = split /\t/; $n++; if ($f[2] eq 'quiet') { $q += $f[3] } else { $s += $f[3] } $c{$_} = 1 for split ' ', $f[4]; }
  printf "%d classes in %d parts, %.0f min of tests for both lanes and %.0f min that must run alone\n", scalar keys %c, $n, $s / 60, $q / 60;
  exit 0;
}

if ($what eq 'report') {
  my ($out, $times) = @ARGV; my ($total, $passed, $other) = (0, 0, 0); my %unknown; my (@failed, @missing, %took, %old, %tests);
  for (lines("$out/tests.txt")) { my (undef, $c, $m, $marks) = split /\t/; $tests{$c}{$m} = $marks; }
  my $groups_quiet = sub { $_[0] =~ /quiet/ ? "quiet" : "any" };
  for (lines("$out/plan.txt")) {
    my ($part, $platform, $kind, undef, $classes) = split /\t/;
    my $xml = join("\n", lines("$out/$part.xml")); my ($exit) = lines("$out/$part.exit"); $exit = '?' unless defined $exit;
    if ($xml !~ m{</test-run>\s*$}) { push @missing, "part $part has no complete result file (Unity exit $exit, see $out/$part.out)"; next; }
    my %met;
    for my $piece (split /(?=<test-case )/, $xml) {
      my ($head) = $piece =~ /^<test-case ([^>]*)>/ or next;
      my %a = $head =~ /([\w-]+)="([^"]*)"/g;
      $total++; $met{$a{classname}}{$a{methodname}} = 1; $took{"$a{classname}.$a{methodname}"} += $a{duration} || 0;
      if ($a{result} eq 'Passed') { $passed++; next; }
      if ($a{result} ne 'Failed') { $other++; push @missing, "$a{fullname} was not run ($a{result})"; next; }
      my ($message) = $piece =~ /<message><!\[CDATA\[(.*?)\]\]>/s; $message = '' unless defined $message;
      $message =~ s/\s*\n\s*/ | /g; push @failed, "$a{fullname}: " . substr($message, 0, 300);
    }
    if ($kind eq "extra") { for (split " ", $classes) { my ($c, $m) = /^(.*)\.(\w+)$/; push @missing, "$_ was asked for but did not run" unless $met{$c}{$m}; } $classes = ""; }
    for my $c (split ' ', $classes) {   # each class of the plan must be in the result with all of its test methods
      my @want = grep { $tests{$c}{$_} !~ /explicit/ && $groups_quiet->($tests{$c}{$_}) eq $kind } sort keys %{ $tests{$c} };
      push @missing, map { "$c.$_ exists but did not run" } grep { !$met{$c}{$_} } @want;
    }
    # what Unity sees in the compiled tests must be what the sources were read as
    my @names = lines("$out/$part.names"); push @missing, "part $part: Unity wrote no list of its tests (Logs/test-names.txt)" unless @names;
    for (@names) { my ($c, $m) = split /\t/; $unknown{"$c.$m"} = 1 unless $tests{$c}{$m}; }
    push @missing, "part $part: Unity exit $exit although no test failed" if $exit ne '0' && $xml !~ /result="Failed"/;
  }
  push @missing, map { "$_ is known to Unity but not to Tools/test-list.sh" } sort keys %unknown;
  for (lines($times)) { my ($t, $s) = split /\t/; $old{$t} = $s; }
  $old{$_} = sprintf('%.2f', $took{$_}) for keys %took;
  if (open(my $f, '>', "$times.new")) { print $f "$_\t$old{$_}\n" for sort keys %old; close $f; rename "$times.new", $times; }
  my $planned = 0; for (lines("$out/plan.txt")) { my (undef, undef, $kind, undef, $classes) = split /\t/; $planned += $kind eq "extra" ? 1 : scalar grep { $_ !~ /explicit/ && $groups_quiet->($_) eq $kind } values %{ $tests{$_} } for split " ", $classes; }
  printf "Planned: %d test methods; a method with several values counts once here and several times below\n", $planned;
  printf "Total %d, passed %d, failed %d%s\n", $total, $passed, scalar @failed, $other ? ", not run $other" : '';
  my @asked = lines("$out/on-request.txt"); print "Only on request, not run: ", join(", ", @asked), "\n" if @asked && !grep { /\textra\t/ } lines("$out/plan.txt");
  print "FAILED  $_\n" for @failed; print "MISSING  $_\n" for @missing;
  exit(@failed || @missing || !$total ? 1 : 0);
}

if ($what eq 'times') {   # collects durations from older result files, the newest last
  my %t;
  for my $f (@ARGV) {
    my $xml = join("\n", lines($f)); my %one;
    while ($xml =~ /<test-case ([^>]*)>/g) { my $h = $1; my %a = $h =~ /([\w-]+)="([^"]*)"/g; $one{"$a{classname}.$a{methodname}"} += $a{duration} || 0 if $a{result} eq 'Passed'; }
    $t{$_} = $one{$_} for keys %one;
  }
  printf "%s\t%.2f\n", $_, $t{$_} for sort keys %t; exit 0;
}
die "unknown: $what";
