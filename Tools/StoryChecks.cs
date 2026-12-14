using System;
using Harbour;

public static class StoryChecks {
    static int count;
    static void Check(bool condition,string label) { if(!condition) throw new Exception(label); count++; Console.WriteLine("PASS: "+label); }
    public static void Main() {
        var s=new CaseState();
        Check(!s.CanPublish && !s.CanDisappear,"New investigation cannot publish or escape");
        s.Add("ledger"); s.Add("tape"); s.Add("photo");
        Check(!s.Add("photo") && s.evidence.Count==3,"Duplicate evidence is ignored");
        Check(!s.CanPublish && !s.CanDisappear,"Evidence without trust cannot unlock protected endings");
        s.meeraTrust=true; s.promised=true;
        Check(s.CanPublish && s.CanDisappear,"Complete trusted investigation offers both protected endings");
        s.threatened=true;
        Check(!s.CanPublish && !s.CanDisappear,"Coercion blocks both protected endings");
        Check(s.MeeraRelationship=="Alienated","Broken trust appears in relationship status");
        s.threatened=false; s.promised=false;
        Check(!s.CanPublish && s.CanDisappear,"Publication requires a promise");
        s.promised=true; s.evidence.Remove("ledger");
        Check(!s.CanPublish && s.CanDisappear,"Escape can proceed without manifest");
        s.Add("ledger"); s.evidence.Remove("tape");
        Check(!s.CanPublish && s.CanDisappear,"Publication requires transfer recording");
        s.Add("tape"); s.evidence.Remove("photo");
        Check(s.CanPublish && !s.CanDisappear,"Escape requires photograph");
        s.devTrusted=true; Check(s.DevRelationship=="Expects your loyalty","Handler remembers pledge");
        s.devChallenged=true; Check(s.DevRelationship=="Suspicious of you","Evidence challenge changes handler relationship");
        Check(EvidenceInfo.All.Length==4,"Four authored clues are available");
        Console.WriteLine(count+" story checks passed.");
    }
}
