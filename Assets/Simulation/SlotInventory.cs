namespace Hills
{
    internal static class SlotInventory
    {
        internal static int Total(PackSlot[] slots,PackSlot kind,bool room)
        {
            int sum=0;
            foreach(var slot in slots)
                if (room && slot.Empty) sum+=kind.Limit;
                else if (slot.Matches(kind)) sum+=room ? slot.Limit-slot.Count : slot.Count;
            return sum;
        }

        internal static bool AddStack(PackSlot[] slots, PackSlot stack)
        {
            if (stack.Count<=0 || (stack.Fresh>0 && stack.Good!=Good.Log && stack.Good!=Good.Grain) ||
                Total(slots,stack,true)<stack.Count) return false;
            // Fill partial stacks before taking another slot, even after rearranging.
            return Fill(slots,ref stack,false) || Fill(slots,ref stack,true);
        }

        internal static bool Fill(PackSlot[] slots,ref PackSlot stack,bool empty)
        {
            for(int i=0; i<slots.Length; i++)
            {
                if (empty ? !slots[i].Empty : !slots[i].Matches(stack)) continue;
                int amount=System.Math.Min(stack.Count,stack.Limit-slots[i].Count);
                if (amount==0) continue;
                slots[i].Merge(stack.Remove(amount));
                if (stack.Empty) return true;
            }
            return false;
        }
    }
}
