
using UnityEngine;

public class SaldiriNoktasi : MonoBehaviour
{
    private MushroomEnemy hedefMantar;
    private GoblinEnemy hedefGoblin;
    private OgreEnemy hedefOgre;
    private OkcuEnemy hedefOkcu;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy"))
            return;

        hedefMantar = collision.GetComponent<MushroomEnemy>();
        hedefGoblin = collision.GetComponent<GoblinEnemy>();
        hedefOgre = collision.GetComponent<OgreEnemy>();
        hedefOkcu = collision.GetComponent<OkcuEnemy>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy"))
            return;

        MushroomEnemy mantar = collision.GetComponent<MushroomEnemy>();
        GoblinEnemy goblin = collision.GetComponent<GoblinEnemy>();
        OgreEnemy ogre = collision.GetComponent<OgreEnemy>();
        OkcuEnemy okcu = collision.GetComponent<OkcuEnemy>();

        if (hedefMantar == mantar)
            hedefMantar = null;

        if (hedefGoblin == goblin)
            hedefGoblin = null;

        if (hedefOgre == ogre)
            hedefOgre = null;

        if (hedefOkcu == okcu)
            hedefOkcu = null;
    }

    public void Saldir()
    {
        if (hedefMantar != null)
            hedefMantar.HasarAl(10);

        if (hedefGoblin != null)
            hedefGoblin.HasarAl(10);

        if (hedefOgre != null)
            hedefOgre.HasarAl(10);

        if (hedefOkcu != null)
            hedefOkcu.HasarAl(10);
    }
}
