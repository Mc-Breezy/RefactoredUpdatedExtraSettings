namespace RefactoredUpdatedExtraSettings
{
    public interface ICheckpointEvent
    {
        public void OnCheckpointReload();
        public void OnCheckpointStored();
    }
}
