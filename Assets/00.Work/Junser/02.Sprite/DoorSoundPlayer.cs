using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorSoundPlayer : MonoBehaviour
{
    [SerializeField] PlatformSoundDataSO sounddata;

    public void PlaySound()
    {
        sounddata.PlaySound(SoundType.PlatformFlip);
    }
}
