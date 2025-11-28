using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PodazanieKamery : MonoBehaviour
{
    GameObject player;
    Vector3 pozycjaGracza;
    Quaternion rotatcjaGracza;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("CinemachineTarget");
    }


    void Update()
    {
        if (player != null)
        {
            pozycjaGracza = player.transform.position;
            rotatcjaGracza = player.transform.rotation;
        }
    }
    void LateUpdate()
    {
        if (pozycjaGracza != null)
        {
            PrzesunKamere();
        }
    }
    void PrzesunKamere()
    {
        gameObject.transform.position = new Vector3(pozycjaGracza.x, pozycjaGracza.y, pozycjaGracza.z);
        gameObject.transform.rotation = new Quaternion(rotatcjaGracza.x, rotatcjaGracza.y, rotatcjaGracza.z, rotatcjaGracza.w);
    }

}
