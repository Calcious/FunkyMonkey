#!/usr/bin/perl
# Unity says nothing when a part of a -testFilter matches no test. This does. Called by Tools/unity.sh:
# Tools/test-list.sh tests | perl Tools/test-filter.pl <filter>
use strict; use warnings;
my @tests = map { my (undef, $class, $test) = split /\t/; "$class.$test" } <STDIN>;
for my $entry (split /;/, $ARGV[0]) {
  next if $entry =~ /^!/ || $entry eq '';
  my @one = $entry =~ /^([^()]*)\(([^()]*\|[^()]*)\)([^()]*)$/ ? map { "$1$_$3" } split /\|/, $2 : ($entry);   # look at each name of "(A|B)" by itself
  for my $name (@one) { (my $plain = $name) =~ s/\(.*//; print "NOTE: the test filter names $name, but no such test exists\n" unless grep { eval { /$name/ } || $_ eq $plain } @tests; }
}
