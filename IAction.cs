namespace Implement
{
    public interface IAction<T>
    {
        void Create(T model);
        List<T> GetAll();
        T GetById(int id);
        void Remove(int id);
    }
}
