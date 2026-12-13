using System.Collections.Generic;

namespace JukeBox
{
    public interface IMusicGenre
    {
        string Name { get; }
        IEnumerable<ISong> Songs { get; }
    }
}