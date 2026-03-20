using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_manager : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject opcoesPanel;
    public GameObject creditosPanel;

    public void OnButtonClick(string buttonName){
        switch (buttonName){
            case "Jogar":
                SceneManager.LoadScene("Game");
                break;

            case "Opções":
                ShowOnlyPanel(opcoesPanel);
                break;

            case "Voltar":
                ShowOnlyPanel(menuPanel);
                break;

            case "Creditos":
                ShowOnlyPanel(creditosPanel);
                break;

            case "Sair":
                Application.Quit();
                break;
        }
    }

    private void ShowOnlyPanel(GameObject panelToShow){
        menuPanel.SetActive(panelToShow == menuPanel);
        opcoesPanel.SetActive(panelToShow == opcoesPanel);
        creditosPanel.SetActive(panelToShow == creditosPanel);
    }
}
