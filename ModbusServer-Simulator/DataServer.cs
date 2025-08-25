using LSY.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusServer_Simulator
{
    /// <summary>
    /// This is test data server class.
    /// It runs in its own task and periodically pulls data from a shared data object and sends an event back to the GUI if the data has changed.
    /// </summary>
    internal class DataServer
    {
        public event EventHandler<bool> DataHasChangedEvent;

        private ImmutableList<UInt16> _current_data = ImmutableList<UInt16>.Empty;

        public DataServer() { }

        public bool StartServer()
        {
            // Run the main task
            Task task1 = Task.Run(() => ServerLoop("Task 1"));

            return true;
        }


        public void ServerLoop(string task_name)
        {

            while(true)
            {
                // Get shared data instance
                SharedDataSingleton<ImmutableList<UInt16>> shared_data_singleton = SharedDataSingleton<ImmutableList<UInt16>>.Instance;

                // Get shared data object
                ImmutableList<UInt16> shared_data_obj = shared_data_singleton.Get();

                // Compare the current copy of data to the new data
                // If there was a change invoke the "DataHasChangedEvent" event.
                if(shared_data_obj.SequenceEqual(_current_data) == false)
                {
                    // This triggers the event to fire on all listeners subscribed.
                    // Note: Coping the event helps avoid the unlikely situation, where a listener unsubscripted (on a different thread)
                    // while the event is being invoked on this thread.
                    var copy_of_event = DataHasChangedEvent;
                    copy_of_event?.Invoke(this, true);
                }

                // Update current stored object
                _current_data = shared_data_obj;

                // Simulate other work
                Task.Delay(100).Wait(); // prevent CPU spin (synchronous wait)
            }

            return;
        }

    }
}
