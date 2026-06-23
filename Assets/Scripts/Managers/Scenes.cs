using UnityEngine;

[CreateAssetMenu(fileName = "Scenes Datas", menuName = "Scriptable Objects/Scenes Datas")]
internal class Scenes : ScriptableObject
{
    [SerializeField] private SceneData[] sceneDatas = new SceneData[0];

    internal SceneData GetRandomPlayScene()
    {
        return sceneDatas[Random.Range(0, sceneDatas.Length)];
    }

    internal SceneData GetSceneByName(string name){
        for (int i = 0; i < sceneDatas.Length; i++)
        {
            if (sceneDatas[i].name == name)
            {
                return sceneDatas[i];
            }
        }
        return null;
    }
}