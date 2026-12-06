OUTBREAK - SOUND FILES
======================

The game loads these files automatically by file name (OutbreakUIManager -> Resources/Audio).

TO CHANGE A SOUND
- Replace the file with one that has the SAME name (any of .wav / .ogg / .mp3, but only one file per name).
- Or drag a clip into the matching "Audio Clips" slot on OutbreakUIManager (OutbreakCanvas) in the Inspector;
  a clip in the Inspector always wins over the file here.
- Delete a file to fall back to the old built-in synth sound.
- Loudness per sound is set in OutbreakUIManager (PlayShootSFX, PlayReloadSFX, ...). Effects here are
  normalised to -1 dB peak; music volume is the BGM source volume (0.22).

FILE             USED FOR                       SOURCE
ui_click         buttons                        [CUSTOM TIM] Sound.zip -> Sound/koin/Media/efect.wav (trimmed, -1 dB)
purchase         shop buy, daily claim, cash    [CUSTOM TIM] Sound.zip -> Sound/tutorial/Media/efect(2).wav (trimmed, -1 dB)
player_hurt      player takes damage            [CUSTOM TIM] Sound.zip -> Sound/suara kilk tombol/Media/efect(3).wav (trimmed, -1 dB)
zombie_attack    zombie bites the player        [CUSTOM TIM] Sound.zip -> Sound/suara kilk tombol/Media/efect(2).wav (trimmed, pitch -4 st, -1 dB)
zombie_death     zombie dies                    [CUSTOM TIM] Sound.zip -> Sound/suara kilk tombol/Media/efect(4).wav (trimmed, pitch -5.5 st, -1 dB)
hit_zombie       bullet hits a zombie           [CUSTOM TIM] Sound.zip -> Sound/efect/Media/efect(6).wav (trimmed, -1 dB)
dry_fire         shooting with no ammo          [CUSTOM TIM] Audio Files/peluru abis_01.wav (take 3 trimmed, -1 dB)
reload           reload (R / empty mag), EQUIP  [CUSTOM TIM] Audio Files/magazine dicabut_01.wav + reload_01.wav (stitched, -1 dB)
ammo_pickup      open ammo box (Q)              [CUSTOM TIM] Audio Files/magazine dicabut_01.wav (mag latch take, -1 dB)

shoot_revolver   LUCKY shot                     [CC0 SEMENTARA] "The Free Firearm Sound Library" - S&W 642 (.38)
shoot_rifle      HAZMAT shot (~9 per second)    [CC0 SEMENTARA] same library - AK-47
shoot_shotgun    BUTCHER shot + pump            [CC0 SEMENTARA] Winchester Model 12 + SpringySpringo shotguncock
heal             medkit (E)                     [CC0 SEMENTARA] "Magic Words + Healing Sound Effect" by Spring Spring
win_jingle       Victory popup                  [CC0 SEMENTARA] "Win Jingle" by Fupi
lose_jingle      Defeat popup                   [CC0 SEMENTARA] "Game Over Trumpet SFX" by 0new4y
bgm              background music (loops)       [CC0 SEMENTARA] "Zombies' March" by yd
