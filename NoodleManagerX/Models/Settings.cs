using ReactiveUI;
using ReactiveUI.SourceGenerators;
using System.Runtime.Serialization;

namespace NoodleManagerX.Models
{
    [DataContract]
    partial class Settings : ReactiveObject
    {
        [Reactive][DataMember] public partial string synthDirectory { get; set; }
        [Reactive][DataMember] public partial bool allowConverts { get; set; }
        [Reactive][DataMember] public partial bool ignoreUpdates { get; set; }
        [Reactive][DataMember] public partial bool getBetas { get; set; }
        [Reactive][DataMember] public partial int previewVolume { get; set; }

        public Settings()
        {
            synthDirectory = "";
            previewVolume = 50;
        }
    }
}
