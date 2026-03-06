using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class TrolleyController : MonoBehaviour
{
    private CinemachineDollyCart cart;   
    float maxPos = 0;
    bool isHit = false;

    // Start is called before the first frame update
    void Start()
    {
        cart = this.gameObject.GetComponent<CinemachineDollyCart>();
        maxPos = cart.m_Path.MaxPos;
    }

    // Update is called once per frame
    void Update()
    {
        if (isHit == false)
        {
            Debug.Log(cart.m_Position);
            if (cart.m_Position >= maxPos)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
