const integer = "integer";
const object = "object";
const array = "array";
const string = "string";
const boolean = "boolean";

const name = "name";
const leve = "level";
const weight = "weight";

const enchantDescription = "Information about an enchantment used to enchant an item.";
const enchantNameDescription = "The name of this enchantment.";
const enchantLevelDescription = "The level of this enchantment.";
const enchantWeightDescription = "The weight for enchant of this enchantment.";

const initialPenalty = {
    type: integer,
    description: "The penalty of your item which you want to enchant.",
    default: 0,
    minimum: 0,
    maximum: 30
} as const;

export const orderInputSchema = {
    type: object,
    properties: {
        wantedList: {
            type: array,
            description: "Enchantments you want to enchant.",
            items: {
                type: object,
                description: enchantDescription,
                properties: {
                    name: {
                        type: string,
                        description: enchantNameDescription
                    },
                    level: {
                        type: integer,
                        description: enchantLevelDescription,
                        minimum: 1
                    },
                    weight: {
                        type: integer,
                        description: enchantWeightDescription,
                        minimum: 1
                    }
                },
                required: [name, leve, weight]
            }
        },
        initialPenalty
    },
    required: ["wantedList"]
} as const;

export const listInputSchema = {
    type: object,
    properties: {
        item: {
            type: string,
            description: "Set the item which you want to list enchantments."
        },
        initialPenalty
    },
    required: ["item"]
} as const;

export const orderingResultsSchema = {
    type: object,
    description: "The result of ordering enchantments, including the penalty, experience levels, and enchantment steps.",
    properties: {
        Penalty: {
            type: integer,
            description: "The item's penalty after all steps. After each anvil operation, the resulting item or book's penalty is max(left penalty, right penalty) + 1."
        },
        MaxExperience: {
            type: integer,
            description: "The maximum anvil level cost across all operations. Each operation costs the right-hand book's total enchantment experience (sum of Level * Weight) plus the prior-work penalty levels of both books; a penalty p adds 2^p - 1 levels (0 when p is 0)."
        },
        TotalExperience: {
            type: integer,
            description: "The sum of the anvil level costs for all operations, including book combinations and applying each completed book to the item. Refer to MaxExperience for the per-operation cost calculation."
        },
        Steps: {
            type: array,
            description: "The ordered steps describe how to apply enchantments to the item. Apply each step's resulting enchantment book in sequence.",
            items: {
                type: array,
                description: "The listed enchantments make up one step and are combined into a single book. Recursively split the list at the largest power of two smaller than its size and join the groups with +; parentheses show pairwise groupings and which combinations to perform first. A + B means apply book B to book A in an anvil, with A on the left and B on the right.",
                items: {
                    type: object,
                    description: enchantDescription,
                    properties: {
                        Name: {
                            type: string,
                            description: enchantNameDescription
                        },
                        Level: {
                            type: integer,
                            description: enchantLevelDescription
                        },
                        Weight: {
                            type: integer,
                            description: enchantWeightDescription
                        },
                        Experience: {
                            type: integer,
                            description: "The experience level required by the enchantment, equal to Level multiplied by Weight."
                        }
                    },
                    required: ["Name", "Level", "Weight", "Experience"]
                }
            }
        },
        IsTooExpensive: {
            type: boolean,
            description: "Whether the maximum experience level exceeds 39."
        },
        IsTooManyPenalty: {
            type: boolean,
            description: "Whether the item's penalty exceeds 6, preventing further enchanting."
        }
    },
    required: ["Penalty", "MaxExperience", "TotalExperience", "Steps", "IsTooExpensive", "IsTooManyPenalty"]
} as const;

export const enchantmentsSchema = {
    type: array,
    description: "Enchantment presets available in the current language.",
    items: {
        type: object,
        description: "An enchantment preset with its supported items and incompatible enchantments.",
        properties: {
            name: {
                type: string,
                description: enchantNameDescription
            },
            level: {
                type: integer,
                description: "The maximum level of the enchantment."
            },
            weight: {
                type: integer,
                description: "The weight for enchantment of this enchantment."
            },
            experience: {
                type: integer,
                description: "The experience level required by this enchantment, equal to level multiplied by weight."
            },
            hidden: {
                type: boolean,
                description: "Whether this enchantment is hidden."
            },
            items: {
                type: array,
                description: "The items this enchantment can be applied to.",
                items: { type: string }
            },
            incompatible: {
                type: array,
                description: "The enchantments that cannot be combined with this enchantment.",
                items: { type: string }
            }
        },
        required: [name, leve, weight, "experience", "items"]
    }
} as const;