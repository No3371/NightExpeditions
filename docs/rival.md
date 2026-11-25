# The rival

The first rogue enforcer who walks away from you becomes Kade, and from then on he remembers you. Walking away means he
runs (on his own, or when he sees someone beside him drop), you let him go after he gives up, you knock him out
non-lethally and either take his gear or leave him be, or he is still standing when you are knocked out or get away from
the fight. An enforcer you kill before then is simply dead, and the next one gets the chance. Until Kade exists, a night
plays exactly as it would without him.

On later nights in the Annex and the Foundry, each room fight from the third room on has a 25% chance to be Kade in
place of whoever was there, at most once a night: about one night in four there. His first line says how your last
meeting ended (he ran, you let him go, you put him down, or he got the better of you), and the first time he comes back
he gives his name. He fights the way a rogue enforcer does, but he is the harder man: 22 health to an enforcer's 16,
defense 12 to 11, and a d8 swing at +5 to hit to an enforcer's d6 at +4. He is never caught off guard, so an ambush gets
no free turn on him, and he never gives up. Hurt, he runs or shouts for help instead. When you put him down he
lives, and he comes back another night. If the hit that put him down was non-lethal, his next line notes you
didn't kill him.

Your save keeps him in `memory.rival_met` (the nights you met him), `memory.rival_fled`, `memory.rival_spared`,
`memory.rival_beaten` and `memory.rival_won` (how those meetings ended), `memory.rival_last` (the latest ending) and
`memory.rival_soft` (1 when the latest time you put him down was a non-lethal hit, otherwise 0). A
meeting you got past by bribing, sneaking, throwing smokes or baiting him still counts in `rival_met` but records no
ending, so `rival_met` can be more than the endings added up. A new game has no Kade. He adds nothing to the Ledger of
the Night beyond what any fight does: once he is Kade he can never be spared, and running from him makes the same noise
as running from anyone.
