using System.Collections.Generic;

namespace AudioManagement
{
    public interface IMusicGenre
    {
        string Name { get; }
        IEnumerable<ISong> Songs { get; }
    }
}