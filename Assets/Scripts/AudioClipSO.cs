using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu()]
public class AudioClipSO : ScriptableObject
{
    public List<AudioClip> deliverSuccess;
    public List<AudioClip> deliverFailde;
    public List<AudioClip> chopSound;
    public List<AudioClip> footSteps;
    public List<AudioClip> objectDrop;
    public List<AudioClip> objectPickup;
    public List<AudioClip> trashSound;
    public List<AudioClip> warningSound;
}
