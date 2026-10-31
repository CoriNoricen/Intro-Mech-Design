using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace MoveBackground_asset_test 
{
	public class MoveBackground : MonoBehaviour 
	{
		public float speed;
		private float x;
        public float m_Offset, m_Count;

        public float m_EndPointR, m_StartPointR, m_EndPointL, m_StartPointL;
        private float m_EndPointRREF, m_StartPointRREF, m_EndPointLREF, m_StartPointLREF;

        private Rigidbody2D m_RB;

        private void Start()
        {

            m_EndPointRREF = m_EndPointR; 
            m_EndPointLREF = m_EndPointL;
            m_StartPointRREF = m_StartPointR; 
            m_StartPointLREF = m_StartPointL;

            m_EndPointR += transform.localPosition.x + Mathf.Abs((m_Offset / m_Count) * m_EndPointRREF);
            m_StartPointR = transform.localPosition.x + m_StartPointRREF - Mathf.Abs(((m_Count - m_Offset) / m_Count) * m_EndPointRREF);

            m_EndPointL += transform.localPosition.x - Mathf.Abs((m_Offset / m_Count) * m_EndPointLREF);
            m_StartPointL = transform.localPosition.x + (m_StartPointLREF - Mathf.Abs(((m_Count - m_Offset) / m_Count) * m_EndPointLREF));
        }

        public void FindPlayerReference(object sender, GameObject player)
        {
            m_RB = player.GetComponent<Rigidbody2D>();
            StartCoroutine(C_MoveBackground());
        }

		private IEnumerator C_MoveBackground()
		{
            while (true)
            {
                yield return new WaitForFixedUpdate();

                x = transform.localPosition.x;
                x += speed * Time.deltaTime * m_RB.linearVelocityX / 5;

                if (x <= m_EndPointR)
                {
                    x = m_StartPointR;

                    m_EndPointL = x;
                    m_StartPointL = m_EndPointR;

                    m_EndPointR = x + m_EndPointRREF;
                    m_StartPointR += m_StartPointRREF + m_EndPointRREF;
                }
                else if (x >= m_EndPointL)
                {
                    x = m_StartPointL;

                    m_EndPointR = x;
                    m_StartPointR = m_EndPointL;

                    m_EndPointL = x + m_EndPointLREF;
                    m_StartPointL += m_StartPointLREF + m_EndPointLREF;
                }

                transform.localPosition = new Vector3(x, transform.localPosition.y, transform.localPosition.z);
            }
        }
	}
}