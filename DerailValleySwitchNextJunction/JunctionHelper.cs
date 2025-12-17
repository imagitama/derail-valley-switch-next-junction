using UnityModManagerNet;

namespace DerailValleySwitchNextJunction;

public static class JunctionHelper
{
    private static UnityModManager.ModEntry.ModLogger Logger => Main.ModEntry.Logger;

    public static void SwitchNextJunction()
    {
        Logger.Log($"Switch next junction");

        var car = PlayerManager.Car;

        var (closestTrack, point) = RailTrack.GetClosest(car.transform.position);

        if (closestTrack == null)
        {
            Logger.Log("Could not get closest track");
            return;
        }

        var nextJunction = Main.settings.SwitchAnyJunction ?
            TrackWalking.GetNextJunction(car, closestTrack, car.rb.velocity) :
            TrackWalking.GetNextUpcomingJunction(car, closestTrack, car.rb.velocity);

        if (nextJunction == null)
        {
            Logger.Log("Could not get next junction");
            return;
        }

        var oldSelectedBranchIdx = nextJunction.selectedBranch;

        nextJunction.Switch(Junction.SwitchMode.REGULAR);

        Logger.Log($"Switched junction={nextJunction} {oldSelectedBranchIdx} => {nextJunction.selectedBranch}");

        if (Main.settings.NotificationDuration > 0)
            NotificationHelper.ShowNotification(
                $"Switched next junction to {GetLabelForJunctionSelectedBranch(nextJunction.selectedBranch)}",
                duration: Main.settings.NotificationDuration
            );
    }

    public static string GetLabelForJunctionSelectedBranch(byte branchIdx)
    {
        switch (branchIdx)
        {
            case 0: return "Left";
            case 1: return "Right";
            default: return "Unknown";
        }
    }
}