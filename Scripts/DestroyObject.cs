using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{

    void Start()
    {
        // Destroy the items I do not need after I have finished with them; Cars, Confetti.
        Destroy(this.gameObject, 2f);
    }

}
