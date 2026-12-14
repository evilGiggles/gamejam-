namespace DialogueEditor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using XNode;

    public enum PortType { None, Input, Output, All }

    public abstract class NodeBase : Node
    {
        [Input] public Nothing before;
        [HideInInspector] public bool isFolded;
        [HideInInspector] public string summary;
        [Output(connectionType = ConnectionType.Multiple)] public Nothing after;

        public abstract string ListName { get; }
        public abstract IList Items { get; }
        public virtual bool ItemInputs => false;
        public virtual bool HasInput(int index) => false;
        public virtual bool HasOutput(int index) => true;
        public string OutputName(int index) => ListName + " " + index;
        public static int ItemIndex(NodePort port) => port.IsDynamic ? int.Parse(port.fieldName.Substring(port.fieldName.LastIndexOf(' ') + 1)) : -1;
    }

    [NodeWidth(350)] public class DialogueNode : NodeBase
    {
        [Serializable] public class DialogueInfo
        {
            public Sprite sprite;
            public int person;
            public PortType type;
            public LocalizedText context = new();
        }

        [HideInInspector] public List<DialogueInfo> dialogueList = new();

        public override string ListName => nameof(dialogueList);
        public override IList Items => dialogueList;
        public override bool ItemInputs => true;
        public override bool HasInput(int index) => (dialogueList[index].type & PortType.Input) != 0;
        public override bool HasOutput(int index) => (dialogueList[index].type & PortType.Output) != 0;
    }
}