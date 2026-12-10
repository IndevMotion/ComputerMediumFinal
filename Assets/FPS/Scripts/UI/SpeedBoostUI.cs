
using System.Collections;
using TMPro;
using UnityEngine;

namespace Unity.FPS.Gameplay
{
    public class SpeedBoostUI : MonoBehaviour
    {
        public TMP_Text BoostActivatedText;
        public float PopupDuration = 1.5f;

        Coroutine m_PopupCoroutine;

        void Awake()
        {
            if (BoostActivatedText != null)
            {
                BoostActivatedText.gameObject.SetActive(false);
            }
        }

        public void ShowBoostActivated()
        {
            if (BoostActivatedText == null)
                return;

            if (m_PopupCoroutine != null)
            {
                StopCoroutine(m_PopupCoroutine);
            }

            BoostActivatedText.gameObject.SetActive(true);
            m_PopupCoroutine = StartCoroutine(HidePopup());
        }

        IEnumerator HidePopup()
        {
            yield return new WaitForSeconds(PopupDuration);

            BoostActivatedText.gameObject.SetActive(false);
            m_PopupCoroutine = null;
        }
    }
}
