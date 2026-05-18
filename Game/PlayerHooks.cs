namespace RainAmbidex
{
    public class PlayerHooks
    {
        private static bool _rightThrowing = false;
        public static void Apply()
        {
            On.Player.ThrowObject += Player_ThrowObject;
            On.Player.Update += Player_Update;
        }

        public static void Unapply()
        {
            On.Player.ThrowObject -= Player_ThrowObject;
            On.Player.Update -= Player_Update;
        }

        private static void Player_Update(On.Player.orig_Update orig, Player self, bool eu)
        {
            orig(self, eu);
            if (!ModOptions.Enabled.Value) return;
            var player = self.playerState.playerNumber;
            bool rightHandThrowPressed = InputConfig.RightHandThrowKey != null
                                         && InputConfig.RightHandThrowKey.CheckRawPressed(player);
            if (rightHandThrowPressed && self.grasps[1] != null)
            {
                Plugin.Log.LogInfo($"Player {player} RIGHT throw triggered");
                _rightThrowing = true;
                self.ThrowObject(1, eu);
                _rightThrowing = false;
            }
        }
        private static void Player_ThrowObject(On.Player.orig_ThrowObject orig, Player self, int grasp, bool eu)
        {
            if (!ModOptions.Enabled.Value)
            {
                orig(self, grasp, eu);
                return;
            }
            if (grasp == 1 && !_rightThrowing)
            {
                Plugin.Log.LogInfo($"Player tried to throw RIGHT hand object using LEFT hand keybind");
                return;
            }
            if (grasp == 0)
            {
                if (self.grasps[0] != null)
                {

                    Plugin.Log.LogInfo($"Player throw input: using LEFT hand, grasp={grasp}, eu={eu}");
                    orig(self, 0, eu);
                }
                return;
            }

            orig(self, grasp, eu);
        }
    }
}