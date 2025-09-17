using UnityEngine;

public class PowerUps : MonoBehaviour
{
    public enum Type
    {
        CoinItem,
        vidaExtra,
        growMushroom,
        StarPower,
    }

    public Type type;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            Collect(player);
        }
    }

    private void Collect(Player player)
    {
        switch (type)
        {
            case Type.CoinItem:
                GameManager.Instance.AddCoin();
                break;

            case Type.vidaExtra:
                GameManager.Instance.AddLife();
                break;

            case Type.growMushroom:
                player.Grow();
                break;

            case Type.StarPower:
                player.Starpower();
                break;
        }

        Destroy(gameObject);
    }
}
