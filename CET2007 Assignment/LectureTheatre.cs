using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment
{
    public class LectureTheatre: Room
    {
        private bool hasMicrophoneSystem;
        public bool HasMicrophoneSystem
        {
            get { return hasMicrophoneSystem; }
            set { hasMicrophoneSystem = value; }
        }
        public LectureTheatre(string id, string name, int capacity, List<string> equipment, bool hasMicrophoneSystem) : base(id, name, capacity, equipment)
        {
            this.hasMicrophoneSystem = hasMicrophoneSystem;
        }
        public override bool IsSuitable(Teaching teaching)
        {
            return base.IsSuitable(teaching);
        }
        public override string ToString()
        {
            return $"Lecture Theatre: {base.ToString()}, Has Microphone System: {this.hasMicrophoneSystem}";
        }
    }
}
