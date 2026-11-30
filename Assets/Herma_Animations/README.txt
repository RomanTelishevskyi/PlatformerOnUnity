HERMA - placeholder silhouette animations  (v5: key poses + holds, one shared stance)
====================================================================================

Skeleton: pelvis > lower spine > chest > neck > head; clavicle > shoulder > elbow > wrist > hand;
hip > knee > ankle > toes. Same proportions in every frame of every clip.

FRAME TIMING: each clip is drawn as key poses plus only the in-betweens it needs (184 frames
in total). Every frame has its own HOLD measured in ticks of 1/24 s (clips.json 'ticks', and
'x3' on the contact sheet). The Unity importer places every sprite at the right time.
Importing by hand? Set the sample rate to 24 and give each sprite 'ticks' samples.

Frames: 320x320 PNG, transparent, facing RIGHT. Pivot: Custom (0.5, 0.0625).
Pixels Per Unit: 128  -> character ~1.65 units tall.

Clip         frames    sec  loop  hit    loop-part speed u/s notes
--------------------------------------------------------------------------------------------------------
Idle              8   3.00   yes  -      -         -         calm breath + weight drift
IdleBreak         6   1.46    no  -      -         -         extra: glance up at the drone; play it now and then from Idle (not every loop)
Walk             12   1.00   yes  -      -         1.01      heel-toe roll, planted feet
Run               8   0.67   yes  -      -         2.43      jog, relaxed arms, planted feet
Jump              3   0.33    no  -      -         -         starts on the push-off (instant response); hold last frame while rising
JumpToFall        3   0.33    no  -      -         -         apex float -> Fall
Fall              4   0.50   yes  -      -         -         loop while falling
Landing           5   0.46    no  -      -         -         short impact absorb; control can return after frame 2
DoubleJump        9   0.62    no  7      -         -         tuck flip; OnHit = boot-thruster kick frame (spawn VFX there)
Crouch            3   0.25    no  -      -         -         fast drop with a small settle; hold last frame (play reversed to stand)
Slide             9   1.04    no  -      3-4       -         hurdler slide; loop the marked frames while sliding; pops up run-ready
Dash              8   0.71    no  -      2-3       -         burst; loop the marked frames for a longer dash
TurnAround        4   0.33    no  -      -         -         quick pivot, ends facing LEFT -> toggle flipX when it finishes
QuickAttack      10   0.88    no  2,5    -         -         jab-cross (1-2): OnHit on each punch
NormalAttack     10   1.00    no  2,5    -         -         lead elbow, then clinch knee: OnHit on each strike
StrongAttack     11   1.00    no  5      -         -         spinning back kick: wind-up, spin, heel to the target
AirAttack         6   0.58    no  2      -         -         dive kick, lead heel first
PushKick          6   0.50    no  2      -         -         extra: lead-leg push kick (teep) to create space
Block             3   0.25    no  -      -         -         forearms up fast; hold last frame
BlockHit          4   0.38    no  -      -         -         extra: pushback when a hit is blocked
Hurt              5   0.50    no  -      -         -         snaps back on impact, control can return after frame 3
Death            22   2.79    no  18     -         -         clutches wound, drops to knees, tries to push up, collapses face down; hold last frame. OnFootstep = knees hit, OnHit = body hits ground
Interact         13   1.42    no  -      2-7       -         palm on the panel: tap, swipe, confirm; loop the marked frames while hacking
Victory          12   1.79    no  -      -         -         emote: exhale, then a two-finger salute

HOW THE CLIPS FIT TOGETHER IN PLAY
----------------------------------
* Idle, attacks, Block, Hurt, Jump, Landing, Interact and Victory all start and end in the same
  relaxed ready stance, so any of them can cut into another with no pop.
* Jump begins on the push-off frame: apply the jump force on the same frame the clip starts.
* Landing / Hurt / TurnAround are short on purpose; let input cancel them early (see notes).
* IdleBreak is a one-off glance up at the drone: play it every 8-15 s of standing still.

MAKING IT FEEL GOOD IN UNITY
----------------------------
1. Move speed must match the gait or feet skate: Walk 1.01 u/s, Run 2.43 u/s at PPU 128.
   Different speed? scale Animator speed = actualSpeed / clipSpeed.
2. Animator transitions for sprites: Has Exit Time OFF for locomotion/attacks, Transition
   Duration 0 (sprites can't crossfade - a non-zero duration only adds input lag).
3. Hit-stop on the OnHit frame: freeze attacker AND target ~0.05s (jab), ~0.08s (cross, elbow,
   knee, push kick), ~0.14s (spinning back kick) via animator.speed = 0. Small camera shake on
   StrongAttack and Landing, 1-frame white flash on the target.
4. Let the player cancel recovery frames into dash/jump/block after the hit frame.
5. Apply damage only on OnHit frames, never during anticipation.
6. Footstep / impact sounds on OnFootstep events, whoosh 1-2 frames before OnHit.

Smears: light translucent ghosts behind fast strikes are baked in (set SMEAR=False in the
script to export clean frames). Grey limbs = far side, white = near side.
