using GTFO.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefactoredUpdatedExtraSettings.Managers
{
    internal class StateMachine<S> where S : struct
    {
        public StateMachine() 
        {
            //Works???
            NetworkAPI.RegisterEvent<S>("Test", (sender, payload) => { });
        }
    }
}
