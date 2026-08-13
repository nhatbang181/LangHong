using System;
using LangHong.Foundation.DomainPrimitives;

namespace LangHong.Narrative.Domain
{
    public sealed class DialogueGraphValidator
    {
        public Result<bool> Validate(DialogueGraph graph)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            var startIndex = graph.IndexOf(graph.StartNodeId);
            if (startIndex < 0)
            {
                return Result<bool>.Failure("narrative.graph.start_node_missing");
            }

            var globalChoiceCount = 0;
            var hasTerminalChoice = false;
            for (var nodeIndex = 0; nodeIndex < graph.NodeCount; nodeIndex++)
            {
                var node = graph.GetNode(nodeIndex);
                for (var choiceIndex = 0; choiceIndex < node.ChoiceCount; choiceIndex++)
                {
                    var choice = node.GetChoice(choiceIndex);
                    for (var previousNodeIndex = 0; previousNodeIndex <= nodeIndex; previousNodeIndex++)
                    {
                        var previousNode = graph.GetNode(previousNodeIndex);
                        var previousChoiceLimit = previousNodeIndex == nodeIndex
                            ? choiceIndex
                            : previousNode.ChoiceCount;
                        for (var previousChoiceIndex = 0;
                             previousChoiceIndex < previousChoiceLimit;
                             previousChoiceIndex++)
                        {
                            if (previousNode.GetChoice(previousChoiceIndex).Id.Equals(choice.Id))
                            {
                                return Result<bool>.Failure("narrative.graph.choice_id_duplicate");
                            }
                        }
                    }

                    globalChoiceCount++;
                    if (choice.IsTerminal)
                    {
                        hasTerminalChoice = true;
                    }
                    else if (graph.IndexOf(choice.NextNodeId) < 0)
                    {
                        return Result<bool>.Failure("narrative.graph.next_node_missing");
                    }
                }
            }

            if (globalChoiceCount == 0 || !hasTerminalChoice)
            {
                return Result<bool>.Failure("narrative.graph.terminal_choice_missing");
            }

            var reachable = new bool[graph.NodeCount];
            var queue = new int[graph.NodeCount];
            var queueHead = 0;
            var queueTail = 0;
            reachable[startIndex] = true;
            queue[queueTail++] = startIndex;
            while (queueHead < queueTail)
            {
                var node = graph.GetNode(queue[queueHead++]);
                for (var choiceIndex = 0; choiceIndex < node.ChoiceCount; choiceIndex++)
                {
                    var choice = node.GetChoice(choiceIndex);
                    if (choice.IsTerminal)
                    {
                        continue;
                    }

                    var nextIndex = graph.IndexOf(choice.NextNodeId);
                    if (!reachable[nextIndex])
                    {
                        reachable[nextIndex] = true;
                        queue[queueTail++] = nextIndex;
                    }
                }
            }

            for (var nodeIndex = 0; nodeIndex < reachable.Length; nodeIndex++)
            {
                if (!reachable[nodeIndex])
                {
                    return Result<bool>.Failure("narrative.graph.node_unreachable");
                }
            }

            var indegrees = new int[graph.NodeCount];
            for (var nodeIndex = 0; nodeIndex < graph.NodeCount; nodeIndex++)
            {
                var node = graph.GetNode(nodeIndex);
                for (var choiceIndex = 0; choiceIndex < node.ChoiceCount; choiceIndex++)
                {
                    var choice = node.GetChoice(choiceIndex);
                    if (!choice.IsTerminal)
                    {
                        indegrees[graph.IndexOf(choice.NextNodeId)]++;
                    }
                }
            }

            queueHead = 0;
            queueTail = 0;
            for (var nodeIndex = 0; nodeIndex < indegrees.Length; nodeIndex++)
            {
                if (indegrees[nodeIndex] == 0)
                {
                    queue[queueTail++] = nodeIndex;
                }
            }

            var processed = 0;
            while (queueHead < queueTail)
            {
                var nodeIndex = queue[queueHead++];
                processed++;
                var node = graph.GetNode(nodeIndex);
                for (var choiceIndex = 0; choiceIndex < node.ChoiceCount; choiceIndex++)
                {
                    var choice = node.GetChoice(choiceIndex);
                    if (choice.IsTerminal)
                    {
                        continue;
                    }

                    var nextIndex = graph.IndexOf(choice.NextNodeId);
                    indegrees[nextIndex]--;
                    if (indegrees[nextIndex] == 0)
                    {
                        queue[queueTail++] = nextIndex;
                    }
                }
            }

            return processed == graph.NodeCount
                ? Result<bool>.Success(true)
                : Result<bool>.Failure("narrative.graph.cycle_detected");
        }
    }
}
