using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField]
    private GameObject itemGetEffectPrefab;

    private GameController gameController;
    private float rotateSpeed;

    public void Setup(GameController gameController)
    {
        this.gameController = gameController;
    }

    private void OnEnable()
    {
        rotateSpeed = Random.Range(10, 100);
    }

    private void Update()
    {
        transform.Rotate(new Vector3(1, 1, 0), rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            itemGetEffectPrefab.SetActive(true);

            gameController.IncreaseScore(5);
            gameObject.SetActive(false);
        }
    }
}
