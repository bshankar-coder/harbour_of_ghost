using System;
using System.Collections.Generic;

namespace Harbour {
    [Serializable]
    public class CaseState {
        public int version = 1;
        public List<string> evidence = new List<string>();
        public bool promised, threatened, meeraTrust, keycard, devChallenged, devTrusted;
        public bool gateOpen, guardResolved;
        public float guardHealth = 100, health = 100;
        public float x = 0, y = 0.15f, z = -19, yaw = 0;
        public bool Has(string id) { return evidence.Contains(id); }
        public bool Add(string id) { if (Has(id)) return false; evidence.Add(id); return true; }
        public bool CanPublish { get { return Has("ledger") && Has("tape") && meeraTrust && promised && !threatened; } }
        public bool CanDisappear { get { return Has("photo") && meeraTrust && !threatened; } }
        public string MeeraRelationship { get { return threatened ? "Alienated" : meeraTrust ? "Trusted ally" : promised ? "Cautiously hopeful" : "Uncertain"; } }
        public string DevRelationship { get { return devChallenged ? "Suspicious of you" : devTrusted ? "Expects your loyalty" : "Watching you"; } }
    }

    public class EvidenceInfo {
        public string id, title, location, text;
        public EvidenceInfo(string i, string t, string l, string s) { id=i; title=t; location=l; text=s; }
        public static readonly EvidenceInfo[] All = {
            new EvidenceInfo("ledger", "The last manifest", "East loading yard", "Six passengers were recorded as refrigerated cargo. Their destination is Warehouse 03. Someone paid to make them disappear."),
            new EvidenceInfo("tape", "Recorded transfer", "West service alley", "A damaged recorder captured Dev authorizing the witness transfer. Raghav was told the people inside were smugglers. This recording can change his mind."),
            new EvidenceInfo("photo", "A promise to return", "Behind the west courtyard", "Meera's brother stands beside the six missing witnesses. On the back: 'If I don't return, keep their names out of the papers.' Meera needs to see this."),
            new EvidenceInfo("panel", "Maintenance bypass", "Warehouse service corner", "A handwritten electrical diagram gives the gate's emergency release sequence. You can open Warehouse 03 without a keycard.")
        };
    }

}
