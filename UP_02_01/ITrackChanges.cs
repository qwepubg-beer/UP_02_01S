using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02_01
{
    internal interface ITrackChanges
    {
        bool HasUnsavedChanges();
    }
}
