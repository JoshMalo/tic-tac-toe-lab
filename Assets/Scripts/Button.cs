using TMPro;
using UnityEngine;

namespace TicTacToe
{
    public class Button : MonoBehaviour
    {


        [SerializeField] GameManager gm;
        [SerializeField] TMP_Text txt;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gm = GameObject.FindFirstObjectByType<GameManager>().GetComponent<GameManager>();
        }


        public void OnClick()
        { 
            gm.UpdateButton = txt;
           
        }
    }
}

