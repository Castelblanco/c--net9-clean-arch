public class ResponseList<T>
{
    public List<T> results { get; set; }
    public long count { get; set; }

    public ResponseList(List<T> results, long count)
    {
        this.results = results;
        this.count = count;
    }
}