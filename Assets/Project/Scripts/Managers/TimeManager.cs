using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : Singleton<TimeManager>
{
    public delegate void OnASecondPassedDelegate();

    public OnASecondPassedDelegate onASecondPassedOnForeground;

    private IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(1f);

            onASecondPassedOnForeground?.Invoke();

            //Profile Achievement
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {

        }
    }

    private void OnApplicationQuit()
    {

    }
}