using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class WinBlock : MonoBehaviour
    {
        [SerializeField] List<Button> buttons;
        [SerializeField] GameObject strikeOut;
        [SerializeField] GameManager gm;

        public bool isWin
        {
            get { return       buttons[0].transform.Find("Text (TMP)").GetComponent<TMP_Text>().text == buttons[1].transform.Find("Text (TMP)").GetComponent<TMP_Text>().text 
                            && buttons[0].transform.Find("Text (TMP)").GetComponent<TMP_Text>().text == buttons[2].transform.Find("Text (TMP)").GetComponent<TMP_Text>().text
                            && buttons[0].transform.Find("Text (TMP)").GetComponent<TMP_Text>().text != ""; }
        }

        public void dispStrikeOut(bool setActive)
        {
            strikeOut.SetActive(setActive);
        }

        public void CheckWin()
        {
            if (isWin)
            {
                Debug.Log("Game Ended");
                strikeOut.SetActive(true);
            
               
                
            }
        }

        private void Start()
        {
            gm = GameObject.FindFirstObjectByType<GameManager>().GetComponent<GameManager>();
            buttons[0].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(CheckWin);
            buttons[1].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(CheckWin);
            buttons[2].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(CheckWin);
            

        }
    }

}