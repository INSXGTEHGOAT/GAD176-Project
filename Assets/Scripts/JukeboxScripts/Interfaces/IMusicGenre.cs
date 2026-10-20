using System.Collections.Generic;

public interface IMusicGenre
{
    string Name { get; }
    List<ISong> Songs { get; }
}
