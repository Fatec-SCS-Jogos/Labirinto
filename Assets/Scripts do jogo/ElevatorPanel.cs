using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ElevatorPanel : MonoBehaviour
{
    public TextMeshProUGUI panelText;
    public TextMeshProUGUI objectiveText;
    public SpriteRenderer panelSpriteRenderer;

    public Sprite painelFechado;
    public Sprite painelPiscando1;
    public Sprite painelPiscando2;
    public Sprite painelAberto;

    public string nextSceneName = "Fase2";

    bool playerNear = false;

    PlayerObjectives playerObjectives;


private void OnTriggerEnter(Collider other)
{
    // Ignora qualquer objeto que não seja o jogador.
    if (!other.CompareTag("Player"))
    {
        return;
    }

    // Procura os objetivos no objeto detectado
    // ou nos objetos pais dele.
    playerObjectives =
        other.GetComponentInParent<PlayerObjectives>();

    // Evita erros se o componente não for encontrado.
    if (playerObjectives == null)
    {
        Debug.LogWarning(
            "O objeto Player não possui PlayerObjectives: "
            + other.name
        );

        return;
    }

    playerNear = true;

    panelText.gameObject.SetActive(true);

    if (playerObjectives.HasAllItems())
    {
        panelText.text =
            "Pressione E para reparar o elevador.";
    }
    else
    {
        panelText.text =
            "Elevador sem energia.\nPreciso encontrar os componentes.";
    }
}




void Update()
{
    if (playerNear &&
    playerObjectives != null &&
    Input.GetKeyDown(KeyCode.E))
    {
        if(playerObjectives.HasAllItems())
        {
            StartCoroutine(RepairElevator());
        }
        else
      {
  panelText.text =
    "Ainda faltam componentes.";

    Invoke(nameof(RestoreObjectives), 2f);
    }
    }
}

void RestoreObjectives()
{
    panelText.text = objectiveText.text;

    Invoke(nameof(HidePanelText), 5f);
}

void HidePanelText()
{
    panelText.gameObject.SetActive(false);
}

IEnumerator RepairElevator()
{
    playerNear = false;

    panelText.text = "Consertando elevador...";

    // Pisca algumas vezes

    for(int i = 0; i < 4; i++)
    {
        panelSpriteRenderer.sprite = painelPiscando1;
        yield return new WaitForSeconds(0.2f);

        panelSpriteRenderer.sprite = painelPiscando2;
        yield return new WaitForSeconds(0.2f);
    }

    // Painel aberto

    panelSpriteRenderer.sprite = painelAberto;

   
    yield return new WaitForSeconds(2f);

    SceneManager.LoadScene(nextSceneName);
}

}