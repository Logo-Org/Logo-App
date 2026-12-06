using System.ComponentModel;

namespace LogoAppBackend.Enums;

public enum DocumentType {

    [Description("Dyplom ukończenia studiów")]
    DegreeStudies,

    [Description("Świadectwo ukończenia studiów podyplomowych")]
    PostgraduateStudies,

    [Description("Dyplom uzyskania tytułu specjalisty")]
    Specialization

}