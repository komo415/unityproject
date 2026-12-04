using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    public GameObject block;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = -3; i <= 3; ++i)
        {
            for (int j = 0; j < 3; ++j)
            {
                var newblock = (GameObject)Instantiate(block);
                newblock.transform.parent = this.transform;//親を指定している（今回は自分自身）
                newblock.transform.localPosition = new Vector3(i, j);//親基準で座標を決めている
                //Instantiate(block, new Vector3(i * 1, j * 1, 0), Quaternion.identity);//どのオブジェクト,どこに,どの向きで
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
