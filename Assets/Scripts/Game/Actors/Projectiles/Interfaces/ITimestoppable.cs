using System.Collections;
using UnityEngine;

public interface ITimestoppable
{
    Color OriginalColour { get; set; }
    bool HasStopped { get; set; }

    void Stop();
    void Resume();

    IEnumerator ResumeMove();
}