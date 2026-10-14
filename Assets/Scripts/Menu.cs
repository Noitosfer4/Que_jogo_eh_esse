using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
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

            case "Creditos":
                ShowOnlyPanel(creditosPanel);
                break;

            case "Voltar":
                ShowOnlyPanel(menuPanel);
                break;

            case "Sair":
                Application.Quit();
                break;
        }
    }

    private void ShowOnlyPanel(GameObject panelToShow){
        menuPanel.SetActive(panelToShow == menuPanel);
        opcoesPanel.SetActive(panelToShow == opcoesPanel);
    }

    public void VoltarParaMenuPrincipal(){
        ShowOnlyPanel(menuPanel);
    }
}