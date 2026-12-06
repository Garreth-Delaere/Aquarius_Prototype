# Archived Frozone experiment

Frozone-before-CoreRefocus01.zip preserves the pre-refocus implementation and both scenes. It is outside Assets and does not compile into the game.

Stage A disables StreamManipulator.enableGuidedConstruction and FirstPersonMotor.enableFrozoneMovement/enableIceSliding in Valley01 and PillarCourse, plus GuidedConstructionFeedback. No active F lesson/card remains. Shared ice geometry and archived methods remain in source to avoid breaking freeform ice or serialization. This is a reversible feature retirement, not a deletion of all shared implementation.

To revisit the experiment, extract into a separate copy and compare deliberately; do not overwrite the current scenes with the archived scenes. The local .checkpoints/Refocus01/before.zip also preserves all scripts and scenes immediately before this task. No commit or push was made.
