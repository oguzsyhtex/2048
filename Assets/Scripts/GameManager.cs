using System.Collections;
using System.Collections.Generic;
using MyGrid;
using UnityEngine;


public class GameManager : MonoBehaviour
{


    [SerializeField] private NumberController numberPrefabs;

    private bool isPressLeft => Input.GetKeyDown(KeyCode.A);
    private bool isPressRight => Input.GetKeyDown(KeyCode.D);
    private bool isPressUp => Input.GetKeyDown(KeyCode.W);
    private bool isPressDown => Input.GetKeyDown(KeyCode.S);

    private void Start()
    {
        Spawn();
    }

    private void Update()
    {
        if (isPressLeft)
            Move(Direction.Left);
        if (isPressDown)
            Move(Direction.Down);
        if (isPressRight)
            Move(Direction.Right);
        if (isPressUp)
            Move(Direction.Up);
    }

    private void Move(Direction direction)
    {
        foreach(var tile in GridManager.Instance.listTile)
        {
            tile.isNew = false;
        }

        var result = GridManager.Instance.GetPriorityTile(direction);
        List<GameObject> listDestroy = new List<GameObject>();
        foreach (var listTile in result)

        {
            foreach(var tile in listTile)
            {
                if (tile.myNumberController)
                {
                    bool isMerge = false;
                    TileController target = tile;
                    TileController next = tile;
                    for (int i = 0; i < 4; i++)
                    {
                        next = next.GetNeighbour(direction);
                        if (next == null) break;
                        if (next.myNumberController)
                        {
                            if (next.myNumberController.Number == tile.myNumberController.Number && !next.isNew)
                            {
                                isMerge = true;
                                target = next;
                            }
                                
                            break;
                        }

                        target = next;
                    }
                    if (isMerge)
                    {
                        var value = tile.myNumberController.Number;
                        listDestroy.Add(tile.myNumberController.gameObject);
                        listDestroy.Add(target.myNumberController.gameObject);

                        tile.myNumberController = null;
                        target.myNumberController = null;

                        value++;
                        Spawn(target, value);
                        continue;
                    }


                    if (target == tile) continue;

                    target.myNumberController = tile.myNumberController;
                    tile.myNumberController = null;
                    target.myNumberController.transform.position = target.transform.position;           
                }
            }
        }

        foreach (var item in listDestroy)
            Destroy(item);

        Spawn();
    } 

    public void Spawn(TileController tile,int numberValue)
    {
        var number = Instantiate(numberPrefabs);
        number.Number = numberValue;

        number.transform.position = tile.transform.position;
        tile.myNumberController = number;
        tile.isNew = true;
    }



    [ContextMenu(nameof(Spawn))]
    public void Spawn()
    {
        var number = Instantiate(numberPrefabs);

        var isOne = Random.value < .75;
        number.Number = isOne ? 1 : 2;

        var listEmptyTile = GridManager.Instance.GetListEmptyTile();

        if (listEmptyTile.Count != 0)
        {
            var index = Random.Range(0, listEmptyTile.Count);
            var tile = listEmptyTile[index];

            tile.myNumberController = number;

            number.transform.position = tile.transform.position;
        }
        else
        {
            //Game Over
        }

    }


}
