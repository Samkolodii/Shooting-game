using UnityEngine;

public class SciFiPistol : Weapon
{
    public override void Reset()
    {
        damage = 50f;
        shotsPerSecond = 2.5f;
        holdToFire = false;
        shotSound = Resources.Load<AudioClip>("ShootingSound/laser_01");

        shotsBeforeOverheat = 10;
        cooldownTime = 5f;

        flashTime = 0.05f;
        flashRange = 4f;
        flashBrightness = 3f;
        flashColor = new Color(0.4f, 0.8f, 1f);
    }
}
