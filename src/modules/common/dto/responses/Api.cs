public class ResponseAPI<T>
{
    public T result { get; set; }

    public ResponseAPI(T result)
    {
        this.result = result;
    }
}