using System;
using System.Collections.Generic;

namespace LangHong.Narrative.Domain
{
    public sealed class DialogueGraph
    {
        private readonly DialogueNode[] nodes;

        public DialogueGraph(
            DialogueGraphId id,
            int version,
            DialogueNodeId startNodeId,
            IReadOnlyList<DialogueNode> nodes)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Dialogue graph ID cannot be empty.", nameof(id));
            }

            if (version <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(version));
            }

            if (string.IsNullOrWhiteSpace(startNodeId.Value))
            {
                throw new ArgumentException("Dialogue start node ID cannot be empty.", nameof(startNodeId));
            }

            if (nodes == null)
            {
                throw new ArgumentNullException(nameof(nodes));
            }

            if (nodes.Count == 0)
            {
                throw new ArgumentException("A dialogue graph needs at least one node.", nameof(nodes));
            }

            this.nodes = new DialogueNode[nodes.Count];
            for (var index = 0; index < nodes.Count; index++)
            {
                var node = nodes[index] ??
                           throw new ArgumentException("Dialogue node cannot be null.", nameof(nodes));
                for (var existingIndex = 0; existingIndex < index; existingIndex++)
                {
                    if (this.nodes[existingIndex].Id.Equals(node.Id))
                    {
                        throw new ArgumentException("Dialogue node IDs must be unique.", nameof(nodes));
                    }
                }

                this.nodes[index] = node;
            }

            Id = id;
            Version = version;
            StartNodeId = startNodeId;
        }

        public DialogueGraphId Id { get; }
        public int Version { get; }
        public DialogueNodeId StartNodeId { get; }
        public int NodeCount => nodes.Length;

        public DialogueNode GetNode(int index)
        {
            return nodes[index];
        }

        public bool TryGetNode(DialogueNodeId id, out DialogueNode node)
        {
            for (var index = 0; index < nodes.Length; index++)
            {
                if (nodes[index].Id.Equals(id))
                {
                    node = nodes[index];
                    return true;
                }
            }

            node = null;
            return false;
        }

        internal int IndexOf(DialogueNodeId id)
        {
            for (var index = 0; index < nodes.Length; index++)
            {
                if (nodes[index].Id.Equals(id))
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
