using UnityEngine;

public class PartInspector : MonoBehaviour
{
    public Camera mainCamera;
    public Transform labelPanel; // Ekranda çýkacak bilgi kutusu
    public UnityEngine.UI.Text labelText; // Kutunun içindeki yazý

    // Parçalarýn orijinal renklerini saklamak için
    private GameObject lastHitObject;
    private Color lastColor;

    void Update()
    {
        // Mouse'un ekran pozisyonundan 3D dünyaya bir ýþýn (Ray) yolla
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Iþýn bir þeye çarptý mý? (Menzil 10 metre)
        if (Physics.Raycast(ray, out hit, 10f))
        {
            GameObject hitObject = hit.collider.gameObject;

            // Eðer yeni bir parçaya bakýyorsak
            if (hitObject != lastHitObject)
            {
                ResetLastObject(); // Önceki parçayý eski haline getir

                // Yeni parçayý kaydet
                lastHitObject = hitObject;

                // Seçilen parçayý hafif parlat (Highlight)
                Renderer rend = hitObject.GetComponent<Renderer>();
                if (rend != null)
                {
                    lastColor = rend.material.color;
                    rend.material.color = Color.yellow; // Seçilince Sarý olsun
                }

                // Ekrana ismini yaz
                ShowLabel(hitObject.name);
            }

            // Etiketi mouse'un yanýna taþý
            if (labelPanel != null)
            {
                labelPanel.position = Input.mousePosition + new Vector3(20, 20, 0);
            }
        }
        else
        {
            // Boþluða bakýyorsak her þeyi sýfýrla
            ResetLastObject();
            HideLabel();
        }
    }

    void ResetLastObject()
    {
        if (lastHitObject != null)
        {
            Renderer rend = lastHitObject.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = lastColor; // Rengi eski haline döndür
            }
            lastHitObject = null;
        }
    }

    void ShowLabel(string text)
    {
        if (labelPanel != null)
        {
            labelPanel.gameObject.SetActive(true);
            labelText.text = text;
        }
    }

    void HideLabel()
    {
        if (labelPanel != null)
        {
            labelPanel.gameObject.SetActive(false);
        }
    }
}