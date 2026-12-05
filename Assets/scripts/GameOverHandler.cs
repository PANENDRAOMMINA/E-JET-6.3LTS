using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    // when enabled: start listening to GameEvents.PlayerCrashed
    // when disabled: stop listening

    private void OnEnable() => GameEvents.PlayerCrashed += OnPlayerCrashed;
    private void OnDisable() => GameEvents.PlayerCrashed -= OnPlayerCrashed;



    // when the player crashes:
    //   stop the spawner        (stopspawning = true)
    //   start the game over animation (enable the Gameover Animator AND set "isgameover" to true)
    //   stop "bg sound"
    //   play "gameover"
    //   stop allowing pause     (ispaused = false)


    public void OnPlayerCrashed()
    {
        GameObject.Find("rocket spawner").GetComponent<spawner>().stopspawning = true;
        Animator anim = GameObject.Find("Gameover").GetComponent<Animator>();
        anim.enabled = true;
        anim.SetBool("isgameover", true);
        audiomanager.instance.stop("bg sound");
        audiomanager.instance.play("gameover");
        pausescript.instance.ispaused = false;
    }
}
