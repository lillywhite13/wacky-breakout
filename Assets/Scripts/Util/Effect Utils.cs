using UnityEngine;
public static class EffectUtils 
{

    #region Properties
    public static bool SpeedupActive
    {
        // accessing the speedup effect from camera
        get { return Camera.main.GetComponent
                <SpeedupEffectMonitor>().SpeedupActive; }
    }

    public static float SpeedupFactor
    {
        // accessing the speedup factor from camera
        get { return Camera.main.GetComponent
                <SpeedupEffectMonitor>().SpeedupFactor; }
    }

    public static float TimeRemaining
    {
        // accessing the time remaining from camera
        get { return Camera.main.GetComponent
                <SpeedupEffectMonitor>().TimeRemaining; }
        
    }

    #endregion
}
