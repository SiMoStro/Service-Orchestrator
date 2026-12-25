
namespace Service.Logger
{
    /// <summary>
    /// Internal interface to connect writers and loggers.
    /// This is not intended for public use and should be implemented
    /// by logger implementations to allow writers to assign themselves
    /// to loggers.
    /// </summary>
    internal interface IInternalLogger
    {
        IWriter? Writer { get; set; }
    }
}
