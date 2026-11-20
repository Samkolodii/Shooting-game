using UnityEngine;

public class RobotRifle : Weapon
{
    public override void Reset()
    {
        damage = 25f;
        shotsPerSecond = 8f;
        holdToFire = true;
        shotSound = Resources.Load<AudioClip>("ShootingSound/laser_01");

        shotsBeforeOverheat = 20;
        cooldownTime = 5f;

        flashTime = 0.1f;
        flashRange = 8f;
        flashBrightness = 5f;
        flashColor = new Color(0.4f, 0.8f, 1f);
    }
    
}
    