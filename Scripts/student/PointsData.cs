using System;

[System.Serializable]
public class GetPointsResponse
{
    public ServerError error;
    public SubjectPointsItem[] items;
}

[System.Serializable]
public class ServerError
{
    public bool isError;
    public string errorText;
}

[System.Serializable]
public class SubjectPointsItem
{
    public int userID;
    public string login;
    public string @object;
    public float avgPoint;
    public PointRecord[] records;
}
[Serializable]
public class PointsError
{
    public bool isError;
    public string errorText;
}

[Serializable]
public class PointRecord
{
    public int id;
    public int idtest;
    public string date;
    public float point;
}


