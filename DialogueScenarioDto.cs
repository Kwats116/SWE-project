using System;

// Intermediate classes used only to deserialize the exported .json file.
// Field names match the JSON exactly (camelCase) so JsonUtility works without attributes.
// Usage: var dto = JsonUtility.FromJson<ScenarioDto>(File.ReadAllText(path));
// Note: JsonUtility ignores unknown fields and leaves missing ones null, so the importer
// must check required fields explicitly (see Data Contract section 5.2).

[Serializable]
public class ChoiceDto
{
    public string choiceId;
    public string choiceText;
    public string targetScenarioId;   // "" means the dialogue ends
}

[Serializable]
public class ScenarioDto
{
    public string schemaVersion;
    public string scenarioId;
    public string scenarioName;
    public string speakerName;
    public string fontFamily;
    public string[] dialogueLines;    // may contain TMP rich text tags: <b>, <i>, <u>
    public ChoiceDto[] choices;
}
