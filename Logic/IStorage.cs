namespace Logic
{
    public interface IStorage
    {
        Notebook Load();
        void Save(Notebook nb);
    }
}
