namespace DialogueEditor
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class OptionNode : NodeBase
    {
        [HideInInspector] public List<LocalizedText> optionList = new();

        public override string ListName => nameof(optionList);
        public override IList Items => optionList;
    }
}
