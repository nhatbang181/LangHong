using System;
using LangHong.Foundation.DomainPrimitives;

namespace LangHong.LiveOpsProgression.Domain
{
    public sealed class QuestProgressEngine
    {
        public Result<QuestProgressState> Apply(
            QuestDefinition definition,
            QuestProgressState current,
            ObjectiveProgressSignal signal)
        {
            ValidateArguments(definition, current);
            if (!current.DefinitionId.Equals(definition.Id) ||
                current.DefinitionVersion != definition.Version ||
                current.ObjectiveCount != definition.ObjectiveCount)
            {
                return Result<QuestProgressState>.Failure("progression.quest.definition_mismatch");
            }

            if (current.Status != QuestProgressStatus.Active)
            {
                return Result<QuestProgressState>.Success(current);
            }

            var amounts = current.CopyObjectiveAmounts();
            var matched = false;
            for (var index = 0; index < definition.ObjectiveCount; index++)
            {
                var objective = definition.GetObjective(index);
                if (!objective.Matches(signal))
                {
                    continue;
                }

                matched = true;
                amounts[index] = Math.Min(
                    objective.TargetAmount,
                    SaturatingAdd(amounts[index], signal.Amount));
            }

            if (!matched)
            {
                return Result<QuestProgressState>.Success(current);
            }

            var completed = true;
            for (var index = 0; index < definition.ObjectiveCount; index++)
            {
                if (amounts[index] < definition.GetObjective(index).TargetAmount)
                {
                    completed = false;
                    break;
                }
            }

            return Result<QuestProgressState>.Success(new QuestProgressState(
                current.DefinitionId,
                current.DefinitionVersion,
                checked(current.Version + 1),
                completed ? QuestProgressStatus.Completed : QuestProgressStatus.Active,
                amounts));
        }

        public Result<QuestProgressState> MarkClaimed(
            QuestDefinition definition,
            QuestProgressState current)
        {
            ValidateArguments(definition, current);
            if (!current.DefinitionId.Equals(definition.Id) ||
                current.DefinitionVersion != definition.Version ||
                current.ObjectiveCount != definition.ObjectiveCount)
            {
                return Result<QuestProgressState>.Failure("progression.quest.definition_mismatch");
            }

            if (current.Status != QuestProgressStatus.Completed)
            {
                return Result<QuestProgressState>.Failure("progression.quest.not_completed");
            }

            return Result<QuestProgressState>.Success(new QuestProgressState(
                current.DefinitionId,
                current.DefinitionVersion,
                checked(current.Version + 1),
                QuestProgressStatus.Claimed,
                current.CopyObjectiveAmounts()));
        }

        private static void ValidateArguments(
            QuestDefinition definition,
            QuestProgressState current)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }
        }

        private static long SaturatingAdd(long current, long addition)
        {
            return long.MaxValue - current < addition
                ? long.MaxValue
                : current + addition;
        }

    }
}
