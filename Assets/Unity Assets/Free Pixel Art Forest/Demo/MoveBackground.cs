using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MoveBackground_asset_test 
{
	public class MoveBackground : MonoBehaviour 
	{
		public float speed;
		private float x;
		public float m_EndPoint;
		public float m_StartPoint;
			
		private GameObject m_PlayerManager;
		private Rigidbody2D m_RB;


        private void Awake()
        {
            m_PlayerManager = GameObject.FindGameObjectWithTag("PlayerController");

            if (m_PlayerManager)
                m_PlayerManager.GetComponent<PlayerManager>().SpawnedPlayer += FindPlayerReference;
            else
                Debug.Log("bababooey");
        }

        private void OnDestroy()
        {
            m_PlayerManager.GetComponent<PlayerManager>().SpawnedPlayer -= FindPlayerReference;
        }

        private void FindPlayerReference(object sender, GameObject player)
        {
            m_RB = player.GetComponent<Rigidbody2D>();
            StartCoroutine(C_MoveBackground());
        }

		private IEnumerator C_MoveBackground()
		{
            while (true)
            {
                yield return new WaitForFixedUpdate();

                x = transform.position.x;
                x += speed * Time.deltaTime * m_RB.linearVelocityX;
                transform.position = new Vector3(x, transform.position.y, transform.position.z);

                if (m_EndPoint < 0)
                {
                    if (x <= m_EndPoint)
                    {
                        x = m_StartPoint;
                        transform.position = new Vector3(x, transform.position.y, transform.position.z);
                    }
                }
                else
                {
                    if (x >= m_EndPoint)
                    {
                        x = m_StartPoint;
                        transform.position = new Vector3(x, transform.position.y, transform.position.z);
                    }
                }
            }
        }
	}
}