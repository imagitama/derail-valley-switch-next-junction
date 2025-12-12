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

        var nextJunction = TrackWalking.GetNextJunction(car, closestTrack, car.rb.velocity);

        if (nextJunction == null)
        {
            Logger.Log("Could not get next junction");
            return;
        }

        var oldSelectedBranch = nextJunction.selectedBranch;

        nextJunction.Switch(Junction.SwitchMode.REGULAR);

        Logger.Log($"Switched junction={nextJunction} {oldSelectedBranch} => {nextJunction.selectedBranch}");
    }
}