using UnityEngine;
using TMPro;
using JetBrains.Annotations;


namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {

        private bool isX = true;

        [SerializeField] private TMP_Text frameTxt;
        [SerializeField] private TMP_Text turnTxt;

      





        private void Start()
        {
            turnTxt.text = "It's player X's turn";
            turnTxt.color = Color.red;
            
        }


        public void UpdateFrame()
        {

            if(frameTxt.text == "")
            {
                if (isX)
                {
                    frameTxt.text = "X";

                    isX = false;
                    turnTxt.text = "It's player O's turn";
                    turnTxt.color = Color.blue;
                    frameTxt.color = Color.red;

                }
                else
                {
                    frameTxt.text = "O";
                    isX = true;
                    turnTxt.text = "It's player X's turn";
                    turnTxt.color = Color.red;
                    frameTxt.color = Color.blue;
                }
            }
            
        }

        public TMP_Text UpdateButton
        {
            get { return frameTxt; }
            set
            {
             
                frameTxt = value;
                UpdateFrame();
            }
        }

       




    }

}

